import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Bet, BetSummary, PlaceBetRequest } from '../../models/bet.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BetService {
  private readonly url = `${environment.apiUrl}/bets`;

  constructor(private http: HttpClient) {}

  placeBet(request: PlaceBetRequest): Observable<Bet> {
    return this.http.post<Bet>(this.url, request);
  }

  getMyBets(raceId?: number): Observable<Bet[]> {
    let params = new HttpParams();
    if (raceId) params = params.set('raceId', raceId.toString());
    return this.http.get<Bet[]>(this.url, { params });
  }

  getSummary(): Observable<BetSummary> {
    return this.http.get<BetSummary>(`${this.url}/summary`);
  }
}
