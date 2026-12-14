import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface LoginResult {
  accessToken: string;
  role: string;
  clientCompanyId: string;
  fullName: string;
}

export interface PagedResult<T> {
  total: number;
  page: number;
  pageSize: number;
  items: T[];
}

export interface TruckDto {
  id: string;
  registrationNumber: string;
  registrationExpiryDate: string;
  insuranceExpiryDate: string;
  status: string;
}

export interface DriverDto {
  id: string;
  fullName: string;
  email: string;
  preferredLanguage: string;
  licenceNumber: string;
  licenceExpiryDate: string;
}

export interface AssignmentDto {
  id: string;
  truckId: string;
  driverId: string;
  assignedAtUtc: string;
  isActive: boolean;
  truck?: TruckDto;
  driver?: DriverDto;
}

export interface LetterTemplateDto {
  id: string;
  name: string;
  subjectEn: string;
  bodyEn: string;
  subjectBn: string;
  bodyBn: string;
}

export interface LetterRuleDto {
  id: string;
  name: string;
  triggerType: string;
  documentType: string;
  daysThreshold: number;
  templateId: string;
  priority: number;
  cooldownDays: number;
  isActive: boolean;
}

export interface DryRunPreviewItem {
  driverId: string;
  driverName: string;
  documentType: string;
  language: string;
  subject: string;
  body: string;
  suppressedByCooldown: boolean;
  reason: string;
}

export interface DryRunResult {
  ruleId: string;
  ruleName: string;
  dryRun: boolean;
  totalMatched: number;
  wouldSendCount: number;
  suppressedCount: number;
  previews: DryRunPreviewItem[];
}

export interface OutboxDto {
  id: string;
  recipientEmail: string;
  language: string;
  renderedSubject: string;
  status: string;
  attemptCount: number;
  createdAtUtc: string;
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5255';

  private authHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('fleethr_token') ?? '';
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  login(email: string, password: string): Observable<LoginResult> {
    return this.http.post<LoginResult>(`${this.baseUrl}/api/auth/login`, { email, password });
  }

  getTrucks(): Observable<PagedResult<TruckDto>> {
    return this.http.get<PagedResult<TruckDto>>(`${this.baseUrl}/api/fleet/trucks`, { headers: this.authHeaders() });
  }

  createTruck(payload: { registrationNumber: string; registrationExpiryDate: string; insuranceExpiryDate: string }): Observable<TruckDto> {
    return this.http.post<TruckDto>(`${this.baseUrl}/api/fleet/trucks`, payload, { headers: this.authHeaders() });
  }

  getDrivers(): Observable<PagedResult<DriverDto>> {
    return this.http.get<PagedResult<DriverDto>>(`${this.baseUrl}/api/fleet/drivers`, { headers: this.authHeaders() });
  }

  createDriver(payload: { fullName: string; email: string; preferredLanguage: string; licenceNumber: string; licenceExpiryDate: string }): Observable<DriverDto> {
    return this.http.post<DriverDto>(`${this.baseUrl}/api/fleet/drivers`, payload, { headers: this.authHeaders() });
  }

  getAssignments(): Observable<AssignmentDto[]> {
    return this.http.get<AssignmentDto[]>(`${this.baseUrl}/api/fleet/assignments`, { headers: this.authHeaders() });
  }

  createAssignment(truckId: string, driverId: string): Observable<AssignmentDto> {
    return this.http.post<AssignmentDto>(`${this.baseUrl}/api/fleet/assignments`, { truckId, driverId }, { headers: this.authHeaders() });
  }

  getTemplates(): Observable<LetterTemplateDto[]> {
    return this.http.get<LetterTemplateDto[]>(`${this.baseUrl}/api/hr/templates`, { headers: this.authHeaders() });
  }

  createTemplate(payload: Omit<LetterTemplateDto, 'id'>): Observable<LetterTemplateDto> {
    return this.http.post<LetterTemplateDto>(`${this.baseUrl}/api/hr/templates`, payload, { headers: this.authHeaders() });
  }

  getRules(): Observable<LetterRuleDto[]> {
    return this.http.get<LetterRuleDto[]>(`${this.baseUrl}/api/hr/rules`, { headers: this.authHeaders() });
  }

  createRule(payload: Omit<LetterRuleDto, 'id'>): Observable<LetterRuleDto> {
    return this.http.post<LetterRuleDto>(`${this.baseUrl}/api/hr/rules`, payload, { headers: this.authHeaders() });
  }

  dryRunRule(ruleId: string): Observable<DryRunResult> {
    return this.http.post<DryRunResult>(`${this.baseUrl}/api/hr/rules/${ruleId}/dry-run`, {}, { headers: this.authHeaders() });
  }

  dispatchRule(ruleId: string): Observable<{ queuedCount: number; suppressedCount: number }> {
    return this.http.post<{ queuedCount: number; suppressedCount: number }>(`${this.baseUrl}/api/hr/rules/${ruleId}/dispatch`, {}, { headers: this.authHeaders() });
  }

  getOutbox(): Observable<PagedResult<OutboxDto>> {
    return this.http.get<PagedResult<OutboxDto>>(`${this.baseUrl}/api/hr/outbox`, { headers: this.authHeaders() });
  }
}
