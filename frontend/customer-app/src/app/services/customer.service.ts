import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../environment';
import { CreateCustomer, Customer } from '../models/models';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private http = inject(HttpClient);
  private url = `${environment.apiUrl}/customers`;

  // Step 4: HTTP POST to ASP.NET Core
  create(dto: CreateCustomer): Observable<Customer> {
    return this.http.post<Customer>(this.url, dto);
  }

  getAll(): Observable<Customer[]> {
    return this.http.get<Customer[]>(this.url);
  }
}
