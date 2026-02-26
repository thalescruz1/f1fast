import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Race, RaceStatus } from '../../models/race.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RaceService {
  private readonly url = `${environment.apiUrl}/races`;

  constructor(private http: HttpClient) {}

  getAll(season?: number, status?: RaceStatus): Observable<Race[]> {
    let params = new HttpParams();
    if (season) params = params.set('season', season.toString());
    if (status) params = params.set('status', status);
    return this.http.get<Race[]>(this.url, { params });
  }

  getById(id: number): Observable<Race> {
    return this.http.get<Race>(`${this.url}/${id}`);
  }
}
