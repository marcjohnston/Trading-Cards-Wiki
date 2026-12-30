import { Component, OnInit, AfterViewInit, ElementRef, ViewChild } from '@angular/core';
import { CardFlipperDialogData } from '../card-flipper-dialog/card-flipper-dialog-data';
import { HttpClient } from '@angular/common/http';
import { GetImageDetails } from './get-image-details';
import { CardFlipperDialogComponent } from '../card-flipper-dialog/card-flipper-dialog.component';
import { MatDialog } from '@angular/material/dialog';
import * as THREE from 'three';
import { DataUrlConverter } from '../modules/data-url-converter/data-url-converter.module';
import { MeshBasicMaterial } from 'three';

@Component({
  selector: 'app-flip-test',
  templateUrl: './flip-test.component.html',
  styleUrls: ['./flip-test.component.scss']
})
export class FlipTestComponent implements OnInit, AfterViewInit {
  @ViewChild('canvas', { static: true }) private _canvasElementRef: ElementRef;
  private _frontTexture: THREE.Texture | null = null;
  private _backTexture: THREE.Texture | null = null;
  private _renderer: THREE.WebGLRenderer;
  private cameraFov = 40;
  private cameraAspectRatio = 1;
  private cameraNearPlane = 1; // Needs to be greater than zero.  A decimal number doesn't have much effect.
  private cameraFarPlane = 5000; // Needs to be at least the 1/2 width of the largest card.
  private clearColor = '#ffffff';
  public yRotation = 0; // In radians -PI ... +PI
  public zoom = 0;
  public maxCameraDistance = 0;
  public minCameraDistance = 0;
  public mouseX: number | null = null;
  public mouseRotation = 0;
  public canvasWidth = 500;
  public canvasHeight = 500;

  constructor(
    private _cardFlipDialog: MatDialog,
    private _httpClient: HttpClient
  ) { }

  private refresh() {
    if (this._frontTexture !== null && this._backTexture !== null) {
      this.minCameraDistance = 3;
      this.maxCameraDistance = this.cameraFarPlane;
      this.zoom = 100;
//      this.canvasWidth = window.innerWidth;
//      this.canvasHeight = window.innerHeight;
      this.render();
    //  const data: CardFlipperDialogData = {
    //    title: "Test",
    //    edgeColor: "#ffffff",
    //    thicknessInPoints: 20,
    //    frontBitmapDataUrls: [ this._frontImage.dataUrl ],
    //    backBitmapDataUrl: this._backImage.dataUrl
    //  };
    //  this._cardFlipDialog.open(CardFlipperDialogComponent, {
    //    height: '630px',
    //    width: '550px',
    //    data
    //  });
    }
  }
  public ngAfterViewInit() {
    this._renderer = new THREE.WebGLRenderer({ canvas: this._canvasElementRef.nativeElement });
  }

  public onRotateY(yRotation: number) {
    this.yRotation = yRotation;
    this.render();
  }

  public onZoom(zoom: number) {
    this.zoom = zoom; // Save the zoom value
    this.render();
  }

  public onMouseDown(event: MouseEvent) {
    this.mouseX = event.clientX;
  }

  public onMouseUp(event: MouseEvent) {
    this.mouseX = null;
  }

  public onMouseMove(event: MouseEvent) {
    if (this.mouseX !== null) {
      this.mouseRotation = (event.clientX - this.mouseX) / 200 * 3.14;
      this.render();
    }
  }

  private render() {
    const cubeWidth = this._frontTexture.image.width;
    const cubeHeight = this._frontTexture.image.height;
    const geometry = new THREE.BoxGeometry(cubeWidth, cubeHeight, 3);
    const cube = new THREE.Mesh(geometry, []);
    const edgeMaterial = new MeshBasicMaterial({ color: '#ffffff' });
    const frontMaterial = new THREE.MeshBasicMaterial({ map: this._frontTexture });
    const backMaterial = new THREE.MeshBasicMaterial({ map: this._backTexture });

    cube.material[0] = edgeMaterial;
    cube.material[1] = edgeMaterial;
    cube.material[2] = edgeMaterial;
    cube.material[3] = edgeMaterial;
    cube.material[4] = frontMaterial;
    cube.material[5] = backMaterial;
    cube.rotation.y = this.yRotation + this.mouseRotation;

    const scene = new THREE.Scene();
    scene.add(cube);

    this.cameraFarPlane = cubeWidth / 2 + this.zoom; // The rendering far plane needs to be at least the distance of the camera from the origin plus half of the card width.
    const camera = new THREE.PerspectiveCamera(this.cameraFov, this.cameraAspectRatio, this.cameraNearPlane, this.cameraFarPlane);

    //camera.position.x = this.cameraX + this._offsetX;
    //camera.position.y = this.cameraY + this._offsetY;
    camera.position.z = this.zoom;
    camera.updateProjectionMatrix();

    this._renderer.setClearColor(this.clearColor);
    this._renderer.render(scene, camera);
  }

  ngOnInit(): void {
    this._httpClient.get("api/images/9773/formats/original/details").toPromise().then((frontImage: GetImageDetails) => {
      DataUrlConverter.toHtmlImageElement(frontImage.dataUrl).then(canvasElement => {
        this._frontTexture = new THREE.Texture(canvasElement);
        this._frontTexture.needsUpdate = true;
        this._frontTexture.minFilter = THREE.LinearFilter;
        this.refresh();
      });
    });
    this._httpClient.get("api/images/9774/formats/original/details").toPromise().then((backImage: GetImageDetails) => {
      DataUrlConverter.toHtmlImageElement(backImage.dataUrl).then(canvasElement => {
        this._backTexture = new THREE.Texture(canvasElement);
        this._backTexture.needsUpdate = true;
        this._backTexture.minFilter = THREE.LinearFilter;
        this.refresh();
      });
    });
  }
}
