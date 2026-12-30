import { EventEmitter } from "@angular/core";
import { SnackBarService } from "../../services/snack-bar/snack-bar.service";
import { Task } from "./task";

const MAXTASKRUNCOUNT = 1;

/**
 * Represents a queue of tasks that perform an action.
 **/
export class TaskQueue {
  public items: Task[] = [];
  private _runCount = 0; // Used to control the number of tasks running simulataneously.
  private _enableCount = 0; // This is the enabled count.  The queue is enabled when > 0.
  public taskCompleted = new EventEmitter();
  private _pushQueue: Task[] = [];

  constructor(
    private _snackBarService: SnackBarService
  ) {
  }

  private loopQueue() {
    if (this._enableCount > 0 && this._runCount < MAXTASKRUNCOUNT && this.length > 0) {
      // Grab the first item.  Don't dequeue it because then the count is less during the long process.
      const currentTask = this.items[0]; // We will always remove the task from the queue, even if it failed so that it is not an endless loop.
      this._runCount++;

      // Run the action.  If the execution passes, all is well with no notification.
      currentTask.execute().then(null, () => {
        // The process failed.  Show the snack bar.
        this._snackBarService.show(`Failed: ${currentTask.title}`);
      }).finally(() => {
        this.items.shift(); // We have to be careful here with the push process.  This shift needs to shift off the item that was peeked.
        this._runCount--;
        this.taskCompleted.emit()

        // If any items were pushed ... push them now.
        this.items.unshift(...this._pushQueue);
        this._pushQueue = [];

        this.loopQueue();
      });
    }
  }
  public get length(): number {
    return this.items.length;
  }

  public push(task: Task) {
    // Push the item into the push queue.
    this._pushQueue.push(task);
  }

  public enqueue(task: Task) {
    this.items.push(task);
    this.loopQueue();
  }

  public get hasChangeTasksQueued(): boolean {
    return this.items.some((_task: Task) => _task.causesChange)
  }

  public get isEnabled(): boolean {
    return this._enableCount > 0;
  }

  public enable() {
    this._enableCount++;
    this.loopQueue();
  }

  public disable() {
    this._enableCount--;
    this.loopQueue();
  }

  public reset() {
    this._enableCount = 0;
    this.items = [];
    this._runCount = 0;
  }
}
