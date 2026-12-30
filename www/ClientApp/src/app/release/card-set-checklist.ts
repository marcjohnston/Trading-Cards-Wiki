import { CardChecklist } from './card-checklist';
import { Checklist } from './checklist';

/**
 * Represents the checklist details for an entire card-set.  The card-set is rendered as the 1st (left-most) entity in the tree-view.
 */
export class CardSetChecklist {
  /**
   * Represents the additional card-set lots the user is in possession of.
   */
  public additionalLots: Checklist[] | null;

  /**
   * Returns the checklist details for each card.
   */
  public cardChecklists: CardChecklist[];

  /**
   * Represents the default card-set lot the user is in possession of.
   */
  public defaultLot: Checklist;

  /**
   * Represents the unique identifier for the card-set.
   */
  public guid: string;

  /**
   * Returns the title of the card-set.
   */
  public title: string;
}
