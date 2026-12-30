export class PutChecklist {
  /**
   * Specify the asking/desired/perceived value of the cards.
   */
  public askValue: number | null;

  /**
   * Specify the amount paid for the card.
   */
  public cost: number | null;

  /**
   * Specify the grade of the card.
   */
  public grade: string | null;

  /**
   * Specify the name for the lot of cards.
   */
  public lotName: string;

  /**
   * Specify any additional notes for the lot of cards.
   */
  public notes: string | null;

  /**
   * Specify the date the user purchased the card.
   */
  public purchaseDate: Date | null;

  /**
   * Specify the quantity on-hand of the card at the same grade.
   */
  public quantity: number;
}
