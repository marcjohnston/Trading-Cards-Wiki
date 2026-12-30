import { FormControl, FormGroup } from '@angular/forms';
import { IdeImageFrame } from './ide-image-frame';

export class IdeCardFace extends FormGroup {
  // Properties
  public imageFrames: IdeImageFrame[] = [];
  public defaultFrameIndex: number;

  /**
   * 
   * @param isFront
   * @param numberOfImagesProperty - The property that represents the number of frames the face should maintain.
   */
  constructor(
    public readonly isFront: boolean
  ) {
    super({
      caption: new FormControl()
    });
  }

  public get caption(): FormControl {
    return this.controls.caption as FormControl;
  }
}
