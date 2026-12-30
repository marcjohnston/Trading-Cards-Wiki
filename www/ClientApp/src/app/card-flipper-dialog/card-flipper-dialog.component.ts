import { AfterViewInit, Component, ElementRef, Inject, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';
import * as THREE from 'three';
import { MeshBasicMaterial } from 'three';
import { DataUrlConverter } from '../modules/data-url-converter/data-url-converter.module';
import { TextureBlendingModule } from '../modules/texture-blending/texture-blending.module';
import { CardFlipperDialogData } from './card-flipper-dialog-data';

// Card thickness are measured in points (0.001").
// The thinnest hobby card is really about 20pt.
// A card thickness is in points so a typical value would be 20.
// We will make 20pt = 3 pixels.  This will make the thinnest card to be represented at about 7pt.
const CARD2CUBETHICKNESSFACTOR = 0.15; 

@Component({
  selector: 'app-card-flipper-dialog',
  templateUrl: './card-flipper-dialog.component.html',
  styleUrls: ['./card-flipper-dialog.component.scss']
})
export class CardFlipperDialogComponent implements OnInit, AfterViewInit, OnDestroy {
  @ViewChild('canvas', { static: true }) private _canvasElementRef: ElementRef;
  public xRotation = 0; // In radians -PI ... +PI
  public yRotation = 0; // In radians -PI ... +PI
  public zRotation = 0; // In radians -PI ... +PI
  public fieldOfRotationView = 0.70;
  public cameraFocalLength = 209;
  public cameraAspectRatioScale = 1;
  public numberOfComposites = 5;
  public clearColor = '#ffffff';
  public width = 500; // This is the width of the card being rendered on the canvas.
  public height = 500;
  public cameraFov = 40;
  public cameraAspectRatio = 1;
  public cameraFarPlane = 5000;
  public cubeX = 0;
  public cubeY = 0;
  public cubeZ = 0;
  public cameraX = 0;
  public cameraY = 0;
  public cameraNearPlane = 1;
  public cameraZ = 600;

  private _backTexture: THREE.Texture = null;
  private _mouseX: number | null = null;
  private _mouseY: number;
  private _offsetX = 0;
  private _offsetY = 0;

  private _renderer: THREE.WebGLRenderer;
  private _radiansOfRotationalView: number;
  private _radiansOfRotationPerComposite: number;
  private _totalNumberOfComposites: number;
  private _centerFrameIndex: number;

  private _frontFrameMaterials: THREE.MeshBasicMaterial[] = [];
  private _frontFrameTextures: THREE.Texture[] = [];

  /** Tracks the number of images that remain to be loaded. */
  private _frontImagesToLoadRemaining = 0;
  private _backMaterial: THREE.MeshBasicMaterial = null;
  public loaded = false;

  constructor(
    @Inject(MAT_DIALOG_DATA) private _cardFlipperData: CardFlipperDialogData
  ) {
  }

  public get title(): string {
    return this._cardFlipperData.title;
  }

  ngOnInit() {
    this.yRotation = 0;
    this.initFrontImages();
    this.initBackImage();
  }

  ngOnDestroy() {
    this.disposeFrontMaterials();
    this.disposeBackMaterials();
  }

  public onZoom(zoom: number) {
    this.cameraZ = zoom; // Save the zoom value
    this.refreshCanvas();
  }

  public get projectionMatrix(): Float32Array | null {
    return null;
  }
  public ngAfterViewInit() {
    this._renderer = new THREE.WebGLRenderer( { canvas: this._canvasElementRef.nativeElement });
  }

  public onMouseDown(event: MouseEvent) {
    this._mouseX = event.screenX;
    this._mouseY = event.screenY;
  }

  public onRotateY(yRotation: number) {
    this.yRotation = yRotation;
    this.refreshCanvas();
  }

  public onRotateX(rotation: number) {
    this.xRotation = rotation;
    this.refreshCanvas();
  }

  public onRotateZ(rotation: number) {
    this.zRotation = rotation;
    this.refreshCanvas();
  }

  public onMouseUp() {
    this._mouseX = null;
  }

  public onMouseMove(event: MouseEvent) {
    if (this._mouseX !== null) {
      this._offsetX += this._mouseX - event.screenX;
      this._offsetY -= this._mouseY - event.screenY;
      this._mouseX = event.screenX;
      this._mouseY = event.screenY;
      }
  }

  private checkAllTexturesLoaded() {
    if (this._backTexture !== null && this._frontImagesToLoadRemaining === 0) {
      this._backMaterial = new THREE.MeshBasicMaterial( { map: this._backTexture });
      const numberOfFrontFrames = this._frontFrameTextures.length;

      if (numberOfFrontFrames === 1) {
        const frameMaterial = new THREE.MeshBasicMaterial( { map: this._frontFrameTextures[0] });
        this._frontFrameMaterials.push(frameMaterial);
      } else {
        // Build composites.
        for (let leftFrameIndex = 0; leftFrameIndex < numberOfFrontFrames - 1; leftFrameIndex++) {
          for (let compositeIndex = 0; compositeIndex < this.numberOfComposites; compositeIndex++) {
            const rightFrameIndex = leftFrameIndex + 1;
            const leftFrameOpacity = 1 - compositeIndex / this.numberOfComposites;
            const leftTexture = this._frontFrameTextures[leftFrameIndex];
            const rightTexture = this._frontFrameTextures[rightFrameIndex];
            const compositeTexture = TextureBlendingModule.blendTextures(leftTexture, rightTexture, leftFrameOpacity);
            const compositeFrameMaterial = new THREE.MeshBasicMaterial( { map: compositeTexture });
            this._frontFrameMaterials.push(compositeFrameMaterial);
          }
        }
      }

      this._radiansOfRotationalView = Math.PI * this.fieldOfRotationView;
      this._radiansOfRotationPerComposite = this._radiansOfRotationalView / this._frontFrameMaterials.length;
      this._totalNumberOfComposites = this._frontFrameMaterials.length;
      this._centerFrameIndex = Math.floor(this._totalNumberOfComposites / 2);

      // Compute the initial zoom.
      this.onZoom(600);
      this.refreshCanvas();
    }
  }

  public onScroll() {
    console.log("Scroll");
  }

  private refreshCanvas() {
    if (this._frontFrameMaterials.length === 0 || this._backMaterial === null) {
      return;
    }

    this.loaded = true;
    let frontFrameMaterial: THREE.MeshBasicMaterial;
    const compositeFrameIndex = Math.round(this.yRotation / this._radiansOfRotationPerComposite);
    const compositeFrameIndexBase0 = compositeFrameIndex + this._centerFrameIndex;
    if (compositeFrameIndexBase0 <= 0) {
      frontFrameMaterial = this._frontFrameMaterials[0];
    } else if (compositeFrameIndexBase0 >= this._totalNumberOfComposites) {
      frontFrameMaterial = this._frontFrameMaterials[this._frontFrameMaterials.length - 1];
    } else {
      frontFrameMaterial = this._frontFrameMaterials[compositeFrameIndexBase0];
    }

    const cubeWidth = this._frontFrameTextures[0].image.width;
    const cubeHeight = this._frontFrameTextures[0].image.height;
    const cardThickness = this._cardFlipperData.thicknessInPoints * CARD2CUBETHICKNESSFACTOR;
    const geometry = new THREE.BoxGeometry(cubeWidth, cubeHeight, cardThickness);
    const cube = new THREE.Mesh(geometry, [ ]);
    const edgeMaterial = new MeshBasicMaterial({ color: this._cardFlipperData.edgeColor });
    cube.material[0] = edgeMaterial;
    cube.material[1] = edgeMaterial;
    cube.material[2] = edgeMaterial;
    cube.material[3] = edgeMaterial;
    cube.material[4] = frontFrameMaterial;
    cube.material[5] = this._backMaterial;
    cube.position.x = this.cubeX;
    cube.position.y = this.cubeY;
    cube.position.z = this.cubeZ;
    cube.rotation.x = this.xRotation;
    cube.rotation.y = this.yRotation;
    cube.rotation.z = this.zRotation;
    const scene = new THREE.Scene();
    scene.add(cube);
    const camera = new THREE.PerspectiveCamera(this.cameraFov, this.cameraAspectRatio, this.cameraNearPlane, this.cameraFarPlane);
    camera.position.x = this.cameraX + this._offsetX;
    camera.position.y = this.cameraY + this._offsetY;
    camera.position.z = this.cameraZ;
    camera.updateProjectionMatrix();
    this._renderer.setClearColor(this.clearColor);
    this._renderer.render(scene, camera);
    geometry.dispose();
    edgeMaterial.dispose();
    frontFrameMaterial.dispose();
  }

  private disposeFrontMaterials() {
    if (this._frontFrameMaterials !== null) {
      this._frontFrameMaterials.forEach(_frontFrameMaterial => _frontFrameMaterial.dispose());
    }
    this._frontFrameMaterials = [];

    if (this._frontFrameTextures !== null) {
      this._frontFrameTextures.forEach(_frontFrameTexture => _frontFrameTexture.dispose());
    }
    this._frontFrameTextures = [];

    this._frontImagesToLoadRemaining = 0;
  }

  private initFrontImages() {
    this.disposeFrontMaterials();
    if (this._cardFlipperData.frontBitmapDataUrls.length > 0) {
      this._frontImagesToLoadRemaining = this._cardFlipperData.frontBitmapDataUrls.length;
      for (let frontImageIndex = 0; frontImageIndex < this._cardFlipperData.frontBitmapDataUrls.length; frontImageIndex++) {
        const frontImage: string = this._cardFlipperData.frontBitmapDataUrls[frontImageIndex];
        if (frontImage !== null) {
          DataUrlConverter.toHtmlImageElement(frontImage).then(canvasElement => {
            this._frontFrameTextures[frontImageIndex] = new THREE.Texture(canvasElement);
            this._frontFrameTextures[frontImageIndex].needsUpdate = true;
            this._frontFrameTextures[frontImageIndex].minFilter = THREE.LinearFilter;
            this._frontImagesToLoadRemaining -= 1;
            this.checkAllTexturesLoaded();
          });
        }
      }
    }
  }

  private disposeBackMaterials() {
    if (this._backMaterial !== null) {
      this._backMaterial.dispose();
    }
    if (this._backTexture !== null) {
      this._backTexture.dispose();
    }
  }

  private initBackImage() {
    this.disposeBackMaterials();
    if (this._cardFlipperData.backBitmapDataUrl !== null) {
      DataUrlConverter.toHtmlImageElement(this._cardFlipperData.backBitmapDataUrl).then(canvasElement => {
        this._backTexture = new THREE.Texture(canvasElement);
        this._backTexture.needsUpdate = true;
        this._backTexture.minFilter = THREE.LinearFilter;
        this.checkAllTexturesLoaded();
      });
    }
  }
}
