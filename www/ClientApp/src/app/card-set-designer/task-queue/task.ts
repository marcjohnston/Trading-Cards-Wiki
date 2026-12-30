import { Promise } from 'es6-promise';

export interface Task {
  execute(): Promise<void>;
  causesChange: boolean;
  title: string;
}
