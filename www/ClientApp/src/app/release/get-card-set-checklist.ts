import { GetChecklist } from './get-checklist';
import { GetCardChecklist } from './get-card-checklist';

export class GetCardSetChecklist {
  /// <summary>
  /// Returns the number of actual cards in the release.  Does not represent the number of cards released by the manufacturer.
  /// </summary>
  public cardChecklists: GetCardChecklist[];

  /// <summary>
  /// Returns the unique identifier for the card-set.
  /// </summary>
  public guid: string;

  /// <summary>
  /// Returns all of the card-set lots associated to the card-set.
  /// </summary>
  public checklists: GetChecklist[] | null;
}
