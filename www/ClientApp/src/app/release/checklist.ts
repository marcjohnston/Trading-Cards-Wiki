/**
  * Represents a single checklist in the UI data model.  These objects have two-way bindings to HTML form elements.  These objects are
  * typically loaded from GetChecklist objects.
  */
export class Checklist {
  /**
   * Returns the asking/desired/perceived value of the cards.
   */
  public askValue: number | null; // This is bound to the input form field.  We need to allow $ and ,

  /**
   * Returns the cost paid for the card.
   */
  public cost: number | null; // This is bound to the input form field.  We need to allow $ and ,

  /**
   * Returns the grade of the card.
   */
  public grade: string; // This is bound to the input form field.

  /**
   * Returns true, when this is a default lot; false, otherwise.  Used to determine if the lot-name can be blank.
   */
  public isDefaultLot: boolean;

  /**
   * Returns the identifer for the lot of cards.
   */
  public lotName: string;

  /**
   * Returns any additional notes for the lot of cards.
   */
  public notes: string;

  /**
   * Returns the date the user purchased the card.
   */
  public purchaseDate: string;

  /**
   * Returns the quantity on-hand of the card at the same grade.
   */
  public quantity: number;

  /**
   * Returns the total value for the lot of card.
   */
  public totalValue: string;
}
