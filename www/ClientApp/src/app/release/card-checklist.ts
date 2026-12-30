import { Checklist } from './checklist';

export class CardChecklist {
  public additionalLots: Checklist[] | null;
  public defaultLot: Checklist;
  public guid: string;
  public number: string;
  public title: string;
  public value: number | null;
  public valueAsOf: Date | null;
}
