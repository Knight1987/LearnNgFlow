import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../environment';
import { AuthResponse, Credentials } from '../models/models';

const KEY = 'auth';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private session = signal<AuthResponse | null>(this.load());

  readonly username = computed(() => this.session()?.username ?? null);
  readonly isLoggedIn = computed(() => {
    const s = this.session();
    return !!s && new Date(s.expiresAtUtc).getTime() > Date.now();
  });

  get token(): string | null {
    return this.isLoggedIn() ? this.session()!.token : null;
  }

  login(c: Credentials): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.apiUrl}/auth/login`, c).pipe(tap(r => this.store(r)));
  }

  register(c: Credentials): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${environment.apiUrl}/auth/register`, c).pipe(tap(r => this.store(r)));
  }

  logout(): void {
    localStorage.removeItem(KEY);
    this.session.set(null);
  }

  private store(r: AuthResponse) {
    localStorage.setItem(KEY, JSON.stringify(r));
    this.session.set(r);
  }

  private load(): AuthResponse | null {
    try { return JSON.parse(localStorage.getItem(KEY) ?? 'null'); } catch { return null; }
  }
}
