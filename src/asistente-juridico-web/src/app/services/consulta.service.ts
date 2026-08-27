import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ConsultaRequest, ConsultaResponse } from '../models/consulta.models';

@Injectable({ providedIn: 'root' })
export class ConsultaService {
  private readonly apiUrl = 'http://localhost:5090/api/consulta';

  constructor(private http: HttpClient) {}

  analyze(request: ConsultaRequest): Observable<ConsultaResponse> {
    return this.http.post<ConsultaResponse>(this.apiUrl, request);
  }
}
