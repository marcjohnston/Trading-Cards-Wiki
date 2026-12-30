import { GetCard } from './get-card';
import { GetImage } from './get-image';
import { GetCardSize } from '../../../card-sizes/get-card-size';

export class GetCardSetDetails {
  public autoNumber: boolean;
  public autoNumberFormat: string;
  public cards: GetCard[];
  public defaultCardIndex: number | null;
  public edgeColor: string;
  public numbering: string;
  public numberOfBackFrames: number;
  public numberOfCards: number;
  public numberOfFrontFrames: number;
  public orphanedImages: GetImage[];
  public releaseId: number;
  public releaseTitle: string;
  public releaseYear: number | null;
  public releaseOwnerUserName: string;
  public releasePrimaryGenreTitle: string;
  public size: GetCardSize;
  public sortOrder: number;
  public thicknessInPoints: number;
  public title: string;
}
