import { GetCardSet } from './get-card-set';
import { CardSetEvent } from './card-set-event';

/**
 * Represents an event where the card-set is either initially loaded or updated.
 * */
export class CardSetUpdatedEvent implements CardSetEvent {
  public cardSet: GetCardSet;
}
