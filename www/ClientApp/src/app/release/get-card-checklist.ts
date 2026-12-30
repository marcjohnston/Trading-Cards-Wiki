import { GetChecklist } from './get-checklist';

export class GetCardChecklist {
  /// <summary>
  /// Returns the unique identifier for the card.
  /// </summary>
  public guid: string;

  /// <summary>
  /// Returns details for all of the cards that the user has on-hand, per grade; null, if the user has none.
  /// </summary>
  public checklists: GetChecklist[] | null;

  /// <summary>
  /// Returns the known value of the card.
  /// </summary>
  public value: number | null;

  /// <summary>
  /// Returns the date for which the value of the card represents.
  /// </summary>
  public valueAsOf: Date | null;
}
