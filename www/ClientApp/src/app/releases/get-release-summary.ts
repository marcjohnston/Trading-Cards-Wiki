import { GetManufacturerDetails } from "../manufacturers/get-manufacturer-details";

export class GetReleaseSummary {
  public cardCount: number;
  public cardSetCount: number;
  public comments: string;
  public day: number | null;
  public id: number;
  public imageCount: number;
  public manufacturer: GetManufacturerDetails | null;
  public month: number | null;
  public title: string;
  public year: number | null;
}
