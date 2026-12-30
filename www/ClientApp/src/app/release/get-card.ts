import { GetChecklist } from './get-checklist';

export class GetCard {
  /// <summary>
  /// Returns the unique identifier for the card.
  /// </summary>
  public guid: string;

  /// <summary>
  /// Returns the card number.
  /// </summary>
  public number: string;

  /// <summary>
  /// Returns true, if the user has possession of the card.
  /// </summary>
  public onHand: GetChecklist[] | null;

  /// <summary>
  /// Returns the title of the card.
  /// </summary>
  public title: string;

  /// <summary>
  /// Returns the known value of the card.
  /// </summary>
  public value: number;

  /// <summary>
  /// Returns the date for which the value of the card represents.
  /// </summary>
  public valueAsOf: Date;
}
