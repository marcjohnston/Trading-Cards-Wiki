import { GetParallelCardMap } from './get-parallel-card-map';

/** 
 * Represents the characteristics of a parallel card-set.
 */
export class GetParallelCardSet {
  /**
   * Returns the unique identifier of the cardset that the parallel cardset is based on.
   */
  public templateCardSetId: number;

  /**
   * Returns a mapping for each card in the parallel cardset to the corresponding base/template card.
   */
  public map: GetParallelCardMap[];
}
