import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { lastValueFrom } from 'rxjs';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App  implements OnInit{
  private http=inject(HttpClient);
  protected readonly title = signal('client');
  protected members= signal<any>([]);
  async ngOnInit() {
    this.members.set(await this.getMember());
  }
  async getMember(){
    try{
      return lastValueFrom( this.http.get('https://localhost:5001/api/members'));
    }catch(error)
    {
      throw(error);
    }
    
  }
}
