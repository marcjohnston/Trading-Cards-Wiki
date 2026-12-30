import * as THREE from 'three';

export class TextureBlendingModule {
  public static deskewImage(image: ImageBitmap) {
    const canvas: HTMLCanvasElement = document.createElement('canvas');
    const drawingContext = canvas.getContext('2d');
    if (drawingContext === null) {
      throw new Error('Unable to obtain 2d context.');
    }
    canvas.width = image.width;
    canvas.height = image.height;
    drawingContext.drawImage(image, 0, 0, image.width, image.height);
    const imageData: ImageData = drawingContext.getImageData(0, 0, image.width, image.height);
    const imageBitmapData: Uint8ClampedArray = imageData.data;
    for (let y = 0; y < image.height; y++) {
      for (let x = 0; x < image.width; x++) {
        const rPos = (y * image.width + x) * 4;
        imageBitmapData[rPos] = 0x00;
        imageBitmapData[rPos + 1] = 0x00;
        imageBitmapData[rPos + 2] = 0x00;
        imageBitmapData[rPos + 3] = 0x00;
      }
    }
    drawingContext.putImageData(imageData, 0, 0);
    return canvas;
  }

  public static blendTextures(leftTexture: THREE.Texture, rightTexture: THREE.Texture, leftImageOpacity: number): THREE.Texture {
    let leftFrameTextureImage = leftTexture.image;
    leftFrameTextureImage = this.deskewImage(leftFrameTextureImage);
    const rightFrameTextureImage = rightTexture.image;
    const imageWidth = leftFrameTextureImage.width;
    const imageHeight = leftFrameTextureImage.height;

    const leftImageCanvas: HTMLCanvasElement = document.createElement('canvas');
    const leftImageDrawingContext = leftImageCanvas.getContext('2d');
    if (leftImageDrawingContext === null) {
      throw new Error('Unable to obtain 2d context of left image.');
    }
    leftImageCanvas.width = imageWidth;
    leftImageCanvas.height = imageHeight;
    leftImageDrawingContext.drawImage(leftFrameTextureImage, 0, 0, imageWidth, imageHeight);

    const rightImageCanvas: HTMLCanvasElement = document.createElement('canvas');
    const rightImageDrawingContext = rightImageCanvas.getContext('2d');
    if (rightImageDrawingContext === null) {
      throw new Error('Unable to obtain 2d context of right image.');
    }
    rightImageCanvas.width = imageWidth;
    rightImageCanvas.height = imageHeight;
    rightImageDrawingContext.drawImage(rightFrameTextureImage, 0, 0, imageWidth, imageHeight);

    const compositeImageCanvas: HTMLCanvasElement = document.createElement('canvas');
    const compositeImageDrawingContext = compositeImageCanvas.getContext('2d');
    if (compositeImageDrawingContext === null) {
      throw new Error('Unable to obtain 2d context of composite image.');
    }
    compositeImageCanvas.width = imageWidth;
    compositeImageCanvas.height = imageHeight;

    const leftImageData: ImageData = leftImageDrawingContext.getImageData(0, 0, imageWidth, imageHeight);
    const rightImageData: ImageData = rightImageDrawingContext.getImageData(0, 0, imageWidth, imageHeight);
    const compositeImageData: ImageData = compositeImageDrawingContext.getImageData(0, 0, imageWidth, imageHeight);
    const leftImageBitmapData: Uint8ClampedArray = leftImageData.data;
    const rightImageBitmapData: Uint8ClampedArray = rightImageData.data;
    const compositeImageBitmapData: Uint8ClampedArray = compositeImageData.data;

    const rightImageOpacity = 1 - leftImageOpacity;
    for (let i = 0; i < leftImageBitmapData.length; i++) {
      compositeImageBitmapData[i] = leftImageBitmapData[i] * leftImageOpacity + rightImageBitmapData[i] * rightImageOpacity;
    }
    compositeImageDrawingContext.putImageData(compositeImageData, 0, 0);

    const texture = new THREE.Texture(compositeImageCanvas);
    texture.needsUpdate = true;
    return texture;
  }
}
