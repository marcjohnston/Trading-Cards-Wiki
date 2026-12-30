import { Component } from '@angular/core';
import { ContactFormGroup } from './contact-form-group';
import { HttpClient } from '@angular/common/http';
import { PostContact } from './post-contact';
import { Router } from '@angular/router';

@Component({
  selector: 'app-contact',
  templateUrl: './contact.component.html',
  styleUrls: ['./contact.component.scss']
})
export class ContactComponent {
  public contactFormGroup = new ContactFormGroup();
  constructor(
    private _httpClient: HttpClient,
    private _router: Router
  ) {
  }

  public onSubmit() {
    const postContact: PostContact = {
      comments: this.contactFormGroup.comments.value,
      emailAddress: this.contactFormGroup.emailAddress.value,
      name: this.contactFormGroup.name.value
    };
    this._httpClient.post("/api/system/contact", postContact).toPromise().then(() => {
      this._router.navigateByUrl(`/`);
    });
  }
}
