import { GetCardFace } from './get-card-face';

export class GetCard {
  public backFace: GetCardFace;
  public frontFace: GetCardFace;
  public flippedOrientation: boolean;
  public guid: string; // The unique identifier of the card.
  public notes: string;
  public number: string;
  public title: string;
  public titleIsFrontCaption: boolean;
}
