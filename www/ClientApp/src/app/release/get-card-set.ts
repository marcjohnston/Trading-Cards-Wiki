import { GetCardSize } from './get-card-size';
import { GetCard } from './get-card';
import { GetDefaultImage } from './get-default-image';
import { GetParallelCardSet } from './get-parallel-card-set';
import { GetChecklist } from './get-checklist';

export class GetCardSet {
  public cards: GetCard[];
  public cardSize: GetCardSize;
  public defaultImage: GetDefaultImage | null;
  public guid: string;
  public imageCount: number;
  public numbering: string;
  public numberOfCards: number;

  /// <summary>
  /// Returns details about the lots of cards the user has of the card.
  /// </summary>
  public onHand: GetChecklist[] | null;

  public parallelOf: GetParallelCardSet | null;
  public title: string;
}
