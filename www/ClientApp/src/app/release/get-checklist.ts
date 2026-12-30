export class GetChecklist {
  /**
   * Returns the asking/desired/perceived value of the cards.
   */
  public askValue: number | null;

  /**
   * Returns the cost paid for the card.
   */
  public cost: number | null;

  /**
   * Returns the grade of the card.
   */
  public grade: string | null;

  /**
   * Returns the identifer for the lot of cards.
   */
  public lotName: string;

  /**
   * Returns any additional notes for the lot of cards.
   */
  public notes: string | null;

  /**
   * Returns the date the user purchased the card.
   */
  public purchaseDate: Date | null;

  /**
   * Returns the quantity on-hand of the card at the same grade.
   */
  public quantity: number;
}
