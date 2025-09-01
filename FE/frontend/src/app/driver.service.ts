import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Driver {
  firstName: string;
  lastName: string;
  age: number;
}

@Injectable({
  providedIn: 'root'
})
export class DriverService {
  private baseUrl = 'http://localhost:5262/api/driver/random';

  constructor(private http: HttpClient) {}

  getRandomDriver(): Observable<Driver> {
    return this.http.get<Driver>(this.baseUrl);
  }
}
