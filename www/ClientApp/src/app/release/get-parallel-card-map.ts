/**
  * Represents a mapping between a parallel card and the corresponding base/template card.
  */
export class GetParallelCardMap {
  /**
   * Returns the unique identifier of the base/template card that the parallel card matches.
   */
  public templateCardGuid: string;

  /**
   * Returns the unique idenfifier of the parallel card.
   */
  public parallelCardGuid: string;
}
