import { PutCardFace } from './put-card-face';

export class PutCard {
  public backFace: PutCardFace;
  public flippedOrientation: boolean;
  public frontFace: PutCardFace;
  public guid: string | null;
  public notes: string;
  public number: string;
  public title: string;
  public titleIsFrontCaption: boolean;
}
