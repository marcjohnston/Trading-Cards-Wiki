import { PutCard } from './put-card';
import { PutImage } from './put-image';

export class PutCardSet {
  public autoNumber: boolean;
  public autoNumberFormat: string;
  public cards: PutCard[];
  public cardSizeId: number;
  public defaultCardIndex: number | null;
  public edgeColor: string;
  public numbering: string;
  public numberOfBackFrames: number;
  public numberOfCards: number;
  public numberOfFrontFrames: number;
  public orphanedImages: PutImage[];
  public sortOrder: number;
  public thicknessInPoints: number;
  public title: string;
}
