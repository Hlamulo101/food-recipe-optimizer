import { Component, inject,signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterOutlet } from '@angular/router';
import { response } from 'express';


@Component({
   imports: [RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  private readonly http =inject(HttpClient);

  readonly apiStatus =signal('Checking API connection...');

  constructor(){
    this.http
        .get< {message :string}>
        ('http://localhost:5115/api/health')
        .subscribe({
          next:(response)=>
            this.apiStatus.set(response.message),
          error: ()=> this.apiStatus.set('Could not connect to the API.'),
        });
  }
}
