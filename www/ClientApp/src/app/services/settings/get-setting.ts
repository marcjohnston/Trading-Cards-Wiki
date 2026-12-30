import { SettingDataTypeEnum } from './setting-data-type-enum';

export class GetSetting {
  public name: string;
  public longDescription: string;
  public shortDescription: string;
  public dataType: SettingDataTypeEnum;
  public intValue: number;
  public dateTimeValue: Date;
  public stringValue: string;
  public bitValue: boolean;
  public floatValue: number;
  public binaryValue: Blob;
}
