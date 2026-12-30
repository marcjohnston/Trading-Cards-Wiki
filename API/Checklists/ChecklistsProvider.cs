using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TradingCardsWiki.Database.Entities;
using Entities = TradingCardsWiki.Database.Entities;

namespace TradingCardsWiki.Providers.Checklists
{
  /// <summary>
  /// Provides the APIs for managing the cards resource that belong to a user.
  /// </summary>
  public class ChecklistsProvider : IChecklistsProvider
  {
    private readonly TradingCardsWikiContext Context;

    /// <summary>
    /// Instantiates a new cards provider.
    /// </summary>
    /// <param name="context"></param>
    public ChecklistsProvider(TradingCardsWikiContext context)
    {
      Context = context;
    }

    /// <inheritdoc/>
    //public async Task<CardDetails[]> FindAsync(string userId)
    //{
    //  Entities.CardLots[] cardLots = await _context.CardLots
    //    .Where(_cardLot => _cardLot.UserId == userId)
    //    .ToArrayAsync();
    //  CardDetails[] cardDetails = cardLots.Select(_release => ToReleaseSummary(_release)).ToArray();
    //  return cardDetails;
    //}

    ///// <inheritdoc/>
    //public async Task<CardLotSetDetails> GetAsync(string userName, string cardGuid)
    //{
    //  // Retrieve the details for the user.
    //  Entities.AspNetUser user = await Context.AspNetUsers.SingleAsync((user) => user.UserName == userName);

    //  // Retrieve the most recent details for the specific card.
    //  Entities.Card card = await Context.Cards
    //    .Where(card => card.Guid == cardGuid)
    //    .OrderByDescending(card => card.Id)
    //    .FirstAsync();

    //  // Retrieve the details for all grades of the cards belonging to that the user and based on the specific card.
    //  Entities.CardLot[]? cardLots = await Context.CardLots
    //    .Include(_cardLot => _cardLot.User)
    //    .Where(_cardLot => _cardLot.CardGuid == cardGuid && _cardLot.UserId == user.Id)
    //    .ToArrayAsync();

    //  return ToCardLotSetDetails(userName, card, cardLots);
    //}

    //private CardLotSetDetails ToCardLotSetDetails(string userName, Entities.Card card, Entities.CardLot[] cardLots)
    //{
    //  return new CardLotSetDetails()
    //  {
    //    Number = card.Number,
    //    OnHand = cardLots.Select(_cardLot => new CardChecklists()
    //    {
    //      AskValue = _cardLot.AskValue,
    //      Cost = _cardLot.Cost,
    //      Grade = _cardLot.Grade,
    //      Quantity = _cardLot.Quantity,
    //      PurchaseDate = _cardLot.PurchaseDate          
    //    }).ToArray(),
    //    Title = card.Title,
    //    UserName = userName,
    //    Value = 0,
    //    ValueAsOfDate = null
    //  };
    //}

    /// <inheritdoc/>
    public async Task<CardSetChecklistDetail[]> GetReleaseAsync(int releaseId, string userName)
    {
      Entities.AspNetUser user = await Context.AspNetUsers.SingleAsync((user) => user.UserName == userName);

      // Retrieve all of the card-sets and cards that belong to the release.  We are not using .Include on the Release because it creates too many rows and
      // has a poor performance.
      int[] cardSetRevisionIds = await Context.CardSetRevisions
        .Where(_cardSetRevision => _cardSetRevision.CardSet.ReleaseId == releaseId)
        .Select(_cardSetRevision => _cardSetRevision.Id)
        .ToArrayAsync();

      // Retrieve all of the card-set checklists associated to all of the card-sets in the release.
      Entities.CardSetChecklist[] cardSetChecklistEntities = Context.CardSetChecklists
        .Include(_cardSetChecklist => _cardSetChecklist.Checklist)
        .Where(_cardSetChecklist => cardSetRevisionIds.Contains(_cardSetChecklist.CardSetRevisionId) && _cardSetChecklist.Checklist.UserId == user.Id)
        .ToArray();

      // Retrieve all of the card checklists relating to those cards for this user.
      Entities.CardChecklist[] cardChecklistEntities = Context.CardChecklists
        .Include(_cardChecklist => _cardChecklist.Checklist) // We need all of the checklist details
        .Include(_cardChecklist => _cardChecklist.Card) // We need the card-set ID
        .Where(_cardChecklist => cardSetRevisionIds.Contains(_cardChecklist.Card.CardSetRevisionId) && _cardChecklist.Checklist.UserId == user.Id)
        .ToArray();

      // Organize all of the card-set checklists into a dictionary.
      Dictionary<int, CardSetChecklistDetail> cardSetChecklistDictionary = new Dictionary<int, CardSetChecklistDetail>();
      foreach (Entities.CardSetChecklist cardSetChecklist in cardSetChecklistEntities)
      {
        if (cardSetChecklistDictionary.TryGetValue(cardSetChecklist.CardSetRevisionId, out CardSetChecklistDetail? cardSetChecklistDetail))
          cardSetChecklistDetail.Checklists = cardSetChecklistDetail.Checklists.Append(ToChecklistDetail(cardSetChecklist.Checklist)).ToArray();
        else
        {
          cardSetChecklistDetail = new CardSetChecklistDetail()
          {
            CardChecklists = default!,
            Checklists = new ChecklistDetail[] 
            { 
              ToChecklistDetail(cardSetChecklist.Checklist) 
            },
            Id = cardSetChecklist.CardSetRevisionId
          };
          cardSetChecklistDictionary.Add(cardSetChecklist.CardSetRevisionId, cardSetChecklistDetail);
        }
      }

      // Organize all of the card-checklists entities into the card-sets dictionary.
      foreach (Entities.CardChecklist cardChecklist in cardChecklistEntities)
      {
        // The dictionary gets us the card-set quickly.
        if (cardSetChecklistDictionary.TryGetValue(cardChecklist.Card.CardSetRevisionId, out CardSetChecklistDetail? cardSetChecklistDetail))
        {
          // We have to find the corresponding card-checklist manually.  No dictionary help here.
          CardChecklistDetail? cardChecklistDetail = cardSetChecklistDetail.CardChecklists?.FirstOrDefault(_cardChecklist => _cardChecklist.Guid == cardChecklist.Card.Guid);

          if (cardChecklistDetail == null)
          {
            // This card-set doesn't have any checklists for this specific card yet.  Create a new card and checklist.
            cardChecklistDetail = ToCardChecklistDetail(cardChecklist);

            // Check to see if this card-set has checklists for other cards.
            if (cardSetChecklistDetail.CardChecklists == null)
            {
              // This card-set does not have any card checklists yet.  Initialize the array with this first card.
              cardSetChecklistDetail.CardChecklists = new CardChecklistDetail[]
              {
                cardChecklistDetail
              };
            }
            else
            {
              // This card-set has checklists for other cards.  Append this card checklist to it.
              cardSetChecklistDetail.CardChecklists = cardSetChecklistDetail.CardChecklists.Append(cardChecklistDetail).ToArray();
            }
          }
          else
          {
            // This card-set already has one or more checklists for this specific card.  Append this checklist to the checklists for this card.
            cardChecklistDetail.Checklists = cardChecklistDetail.Checklists.Append(ToChecklistDetail(cardChecklist.Checklist)).ToArray();
          }
        }
        else
        {
          // This card belongs to a card-set where there were no card-set checklists.  We need to make one now and add the card.
          cardSetChecklistDetail = new CardSetChecklistDetail()
          {
            CardChecklists = new CardChecklistDetail[]
            {
              ToCardChecklistDetail(cardChecklist)
            },
            Checklists = default!, // These are card-set checklists.  There are none.
            Id = cardChecklist.Card.CardSetRevisionId
          };

          // Now add this card-set to the dictionary.
          cardSetChecklistDictionary.Add(cardChecklist.Card.CardSetRevisionId, cardSetChecklistDetail);
        }
      }

      return cardSetChecklistDictionary.Values.ToArray();
    }

    private static CardChecklistDetail ToCardChecklistDetail(Entities.CardChecklist cardChecklist)
    {
      return new CardChecklistDetail()
      {
        Checklists = new ChecklistDetail[]
        {
          ToChecklistDetail(cardChecklist.Checklist)
        },
        Guid = cardChecklist.Card.Guid,
        Value = null,
        ValueAsOf = null
      };
    }

    private static ChecklistDetail ToChecklistDetail(Entities.Checklist checklist)
    {
      return new ChecklistDetail()
      {
        AskValue = checklist.AskValue,
        Cost = checklist.Cost,
        Grade = checklist.Grade,
        LotName = checklist.LotName,
        Notes = checklist.Notes,
        Quantity = checklist.Quantity,
        PurchaseDate = checklist.PurchaseDate
      };
    }

    //private static CardSetChecklist ToCardSetChecklist(int cardSetId, Dictionary<int, List<Entities.Checklist>>? cardSetLotDetailsDictionary, Dictionary<string, List<Entities.Checklist>>? cardLotDetailsDictionary)
    //{
    //  ChecklistDetail[]? onHand = null;
    //  if (cardSetLotDetailsDictionary != null)
    //  {
    //    if (cardSetLotDetailsDictionary.TryGetValue(cardSet.Id, out List<Entities.Checklist>? cardSetLotDetails))
    //      onHand = cardSetLotDetails.Select(_lotDetail => ToLotDetail(_lotDetail)).ToArray();
    //  }

    //  return new CardSetChecklist
    //  {
    //    CardChecklists = sortedCards.Select(_card => ToCardSummary(_card, cardLotDetailsDictionary)).ToArray(),
    //    Id = cardSetId,
    //    Checklists = onHand,
    //  };
    //}

    /// <inheritdoc/>
    public async Task UpdateCardSetAsync(UpdateCardSetChecklist updateCardSetLot)
    {
      // Retrieve the current/unexpired card set revision for this card-set.
      Entities.CardSetRevision? cardSetRevision = await Context.CardSetRevisions.SingleOrDefaultAsync(_cardSetRevision => _cardSetRevision.CardSetGuid == updateCardSetLot.CardSetGuid && _cardSetRevision.Expired == null);
      if (cardSetRevision == null)
        throw new Exception("Card-set does not exist.");

      // Retrieve the details for the user.
      Entities.AspNetUser? user = await Context.AspNetUsers.SingleOrDefaultAsync(_user => _user.UserName == updateCardSetLot.UserName);
      if (user == null)
        throw new Exception("User does not exist.");

      // Retrieve all of the existing records.
      CardSetChecklist[]? allCardSetChecklistEntities = await Context.CardSetChecklists
        .Where(_cardSetChecklist => _cardSetChecklist.CardSetRevision.CardSetGuid == updateCardSetLot.CardSetGuid && _cardSetChecklist.Checklist.UserId == user.Id)
        .ToArrayAsync();

      // Create empty PK Checklists to delete because we are not loading/including them.
      Entities.Checklist[] allChecklistEntities = allCardSetChecklistEntities.Select(_cardSetChecklist => new Checklist { Id = _cardSetChecklist.ChecklistId }).ToArray();

      // Remove all of the existing user card details.
      Context.RemoveRange(allCardSetChecklistEntities);
      Context.RemoveRange(allChecklistEntities);

      // Add the new user card details records.
      if (updateCardSetLot.Checklists != null)
      {
        foreach (UpdateChecklist updateCardSetChecklists in updateCardSetLot.Checklists)
        {
          CardSetChecklist cardSetChecklist = new CardSetChecklist()
          {
            CardSetRevisionId = cardSetRevision.Id,
            Checklist = new Entities.Checklist()
            {
              AskValue = updateCardSetChecklists.AskValue,
              Cost = updateCardSetChecklists.Cost,
              Grade = updateCardSetChecklists.Grade,
              LotName = updateCardSetChecklists.LotName ?? "",
              Notes = updateCardSetChecklists.Notes,
              PurchaseDate = updateCardSetChecklists.PurchaseDate,
              Quantity = updateCardSetChecklists.Quantity,
              User = user
            }
          };
          if (!isEmptyChecklist(cardSetChecklist.Checklist))
            Context.CardSetChecklists.Add(cardSetChecklist);
        }
      }
      await Context.SaveChangesAsync();
    }

    private bool isEmptyChecklist(Entities.Checklist checklist)
    {
      return ((checklist.AskValue == 0 || checklist.AskValue == null) &&
        (checklist.Cost == 0 || checklist.Cost == null) &&
        (checklist.Grade == "" || checklist.Grade == null) &&
        (checklist.LotName == "" || checklist.LotName == "untitled lot") &&
        (checklist.Notes == "" || checklist.Notes == null) &&
        checklist.PurchaseDate == null &&
        checklist.Quantity == 0);
    }

    /// <inheritdoc/>
    public async Task UpdateCardAsync(UpdateCardChecklist updateCardLotSet)
    {
      // Ensure the card has a valid guid specified.
      if (updateCardLotSet.CardGuid == null)
        throw new Exception("Must specify card unique identifier.");

      // Retrieve the current details of the card that we are creating the checklist against.
      Entities.Card? card = await Context.Cards.SingleOrDefaultAsync(_card => _card.Guid == updateCardLotSet.CardGuid && _card.CardSetRevision.Expired == null);
      if (card == null)
        throw new Exception("Card currently does not exist.");

      // Retrieve the details for the user.
      Entities.AspNetUser? user = await Context.AspNetUsers.SingleOrDefaultAsync(_user => _user.UserName == updateCardLotSet.UserName);
      if (user == null)
        throw new Exception("User does not exist.");

      // Retrieve all of the existing checklists for this user and this card.
      Entities.CardChecklist[]? allCardChecklistEntities = await Context.CardChecklists
        .Where(_cardChecklist => _cardChecklist.Card.Guid == updateCardLotSet.CardGuid && _cardChecklist.Checklist.UserId == user.Id)
        .ToArrayAsync();

      // Create empty PK Checklists to delete.
      Entities.Checklist[] allChecklistEntities = allCardChecklistEntities.Select(_cardChecklist => new Checklist { Id = _cardChecklist.ChecklistId }).ToArray();

      // Remove all of the existing user card details.
      Context.RemoveRange(allCardChecklistEntities);
      Context.RemoveRange(allChecklistEntities);

      // Add the new user card details records.
      if (updateCardLotSet.OnHand != null)
      {
        foreach (UpdateChecklist updateCardChecklists in updateCardLotSet.OnHand)
        {
          if (updateCardChecklists != null)
          {
            Entities.CardChecklist cardChecklist = new Entities.CardChecklist()
            {
              CardId = card.Id, // We are using the PK for the card table for this FK.  This is allowing us to know which version of the card the checklist was based on--in case there are updates to the card.
              Checklist = new Entities.Checklist()
              {
                AskValue = updateCardChecklists.AskValue,
                Cost = updateCardChecklists.Cost,
                Grade = updateCardChecklists.Grade,
                LotName = updateCardChecklists.LotName,
                Notes = updateCardChecklists.Notes,
                PurchaseDate = updateCardChecklists.PurchaseDate,
                Quantity = updateCardChecklists.Quantity,
                User = user
              }
            };
            if (!isEmptyChecklist(cardChecklist.Checklist))
              Context.CardChecklists.Add(cardChecklist);
          }
        }
      }
      await Context.SaveChangesAsync();
    }
  }
}
