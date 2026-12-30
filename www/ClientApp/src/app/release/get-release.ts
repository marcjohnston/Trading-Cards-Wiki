import { GetCardSet } from "./get-card-set";
import { GetManufacturerDetails } from "../manufacturers/get-manufacturer-details";

export class GetRelease {
  public cardSets: GetCardSet[] | null;
  public comments: string;
  public day: number | null;
  public id: number;
  public manufacturer: GetManufacturerDetails | null;
  public month: number | null;
  public ownerUserName: string | null;
  public title: string;
  public year: number | null;
}
