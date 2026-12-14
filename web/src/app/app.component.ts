import { CommonModule } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  ApiService,
  AssignmentDto,
  DriverDto,
  DryRunResult,
  LetterRuleDto,
  LetterTemplateDto,
  OutboxDto,
  TruckDto,
} from './services/api.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css',
})
export class AppComponent {
  private readonly api = inject(ApiService);

  readonly disabledNavItems = ['Employees', 'Attendance', 'Payroll'];
  readonly userFullName = signal<string>(sessionStorage.getItem('fleethr_name') ?? '');
  readonly userRole = signal<string>(sessionStorage.getItem('fleethr_role') ?? '');
  readonly errorMessage = signal<string>('');
  readonly statusMessage = signal<string>('');

  // Auth form
  email = '';
  password = '';

  // Fleet state
  trucks = signal<TruckDto[]>([]);
  drivers = signal<DriverDto[]>([]);
  assignments = signal<AssignmentDto[]>([]);
  newTruckReg = '';
  newTruckRegExpiry = '';
  newTruckInsExpiry = '';
  newDriverName = '';
  newDriverEmail = '';
  newDriverLang = 'bn';
  newDriverLicence = '';
  newDriverLicenceExpiry = '';
  selectedTruckId = '';
  selectedDriverId = '';

  // HR Letters state
  templates = signal<LetterTemplateDto[]>([]);
  rules = signal<LetterRuleDto[]>([]);
  outbox = signal<OutboxDto[]>([]);
  dryRunResult = signal<DryRunResult | null>(null);

  newRuleName = '';
  newRuleTrigger = 'ExpiringSoon';
  newRuleDocType = 'DriverLicence';
  newRuleDays = 7;
  newRulePriority = 50;
  newRuleCooldown = 7;
  selectedTemplateId = '';

  constructor() {
    if (this.userRole()) {
      this.loadRoleData();
    }
  }

  login(): void {
    this.errorMessage.set('');
    this.statusMessage.set('');
    this.api.login(this.email, this.password).subscribe({
      next: (res) => {
        sessionStorage.setItem('fleethr_token', res.accessToken);
        sessionStorage.setItem('fleethr_role', res.role);
        sessionStorage.setItem('fleethr_name', res.fullName);
        this.userRole.set(res.role);
        this.userFullName.set(res.fullName);
        this.loadRoleData();
      },
      error: (err) => {
        if (err?.status === 0) {
          this.errorMessage.set('Cannot reach API server at http://localhost:5255. Ensure the .NET API is running.');
        } else {
          this.errorMessage.set(err?.error?.message ?? 'Sign-in failed.');
        }
      },
    });
  }

  logout(): void {
    sessionStorage.clear();
    this.userRole.set('');
    this.userFullName.set('');
    this.trucks.set([]);
    this.drivers.set([]);
    this.assignments.set([]);
    this.templates.set([]);
    this.rules.set([]);
    this.outbox.set([]);
    this.dryRunResult.set(null);
  }

  loadRoleData(): void {
    const role = this.userRole();
    if (role === 'FleetManager') {
      this.api.getTrucks().subscribe({ next: (r) => this.trucks.set(r.items), error: (e) => this.handleErr(e) });
      this.api.getDrivers().subscribe({ next: (r) => this.drivers.set(r.items), error: (e) => this.handleErr(e) });
      this.api.getAssignments().subscribe({ next: (r) => this.assignments.set(r), error: (e) => this.handleErr(e) });
    } else if (role === 'HrOfficer') {
      this.api.getTemplates().subscribe({
        next: (r) => {
          this.templates.set(r);
          if (r.length > 0 && !this.selectedTemplateId) {
            this.selectedTemplateId = r[0].id;
          }
        },
        error: (e) => this.handleErr(e),
      });
      this.api.getRules().subscribe({ next: (r) => this.rules.set(r), error: (e) => this.handleErr(e) });
      this.api.getOutbox().subscribe({ next: (r) => this.outbox.set(r.items), error: (e) => this.handleErr(e) });
    }
  }

  addTruck(): void {
    this.clearMessages();
    this.api
      .createTruck({
        registrationNumber: this.newTruckReg,
        registrationExpiryDate: this.newTruckRegExpiry,
        insuranceExpiryDate: this.newTruckInsExpiry,
      })
      .subscribe({
        next: () => {
          this.statusMessage.set('Truck added.');
          this.newTruckReg = '';
          this.loadRoleData();
        },
        error: (e) => this.handleErr(e),
      });
  }

  addDriver(): void {
    this.clearMessages();
    this.api
      .createDriver({
        fullName: this.newDriverName,
        email: this.newDriverEmail,
        preferredLanguage: this.newDriverLang,
        licenceNumber: this.newDriverLicence,
        licenceExpiryDate: this.newDriverLicenceExpiry,
      })
      .subscribe({
        next: () => {
          this.statusMessage.set('Driver added.');
          this.newDriverName = '';
          this.newDriverEmail = '';
          this.newDriverLicence = '';
          this.loadRoleData();
        },
        error: (e) => this.handleErr(e),
      });
  }

  assignTruck(): void {
    this.clearMessages();
    this.api.createAssignment(this.selectedTruckId, this.selectedDriverId).subscribe({
      next: () => {
        this.statusMessage.set('Assignment created.');
        this.loadRoleData();
      },
      error: (e) => this.handleErr(e),
    });
  }

  addRule(): void {
    this.clearMessages();
    this.api
      .createRule({
        name: this.newRuleName,
        triggerType: this.newRuleTrigger,
        documentType: this.newRuleDocType,
        daysThreshold: this.newRuleDays,
        templateId: this.selectedTemplateId,
        priority: this.newRulePriority,
        cooldownDays: this.newRuleCooldown,
        isActive: true,
      })
      .subscribe({
        next: () => {
          this.statusMessage.set('HR rule saved.');
          this.newRuleName = '';
          this.loadRoleData();
        },
        error: (e) => this.handleErr(e),
      });
  }

  runDryRun(ruleId: string): void {
    this.clearMessages();
    this.api.dryRunRule(ruleId).subscribe({
      next: (res) => {
        this.dryRunResult.set(res);
        this.statusMessage.set(`Dry run complete: ${res.wouldSendCount} ready, ${res.suppressedCount} suppressed.`);
      },
      error: (e) => this.handleErr(e),
    });
  }

  runDispatch(ruleId: string): void {
    this.clearMessages();
    this.api.dispatchRule(ruleId).subscribe({
      next: (res) => {
        this.statusMessage.set(`Dispatched: ${res.queuedCount} queued, ${res.suppressedCount} suppressed.`);
        this.loadRoleData();
      },
      error: (e) => this.handleErr(e),
    });
  }

  private clearMessages(): void {
    this.errorMessage.set('');
    this.statusMessage.set('');
  }

  private handleErr(err: { error?: { message?: string; details?: { message: string }[] } }): void {
    const base = err?.error?.message ?? 'Request failed.';
    const details = err?.error?.details?.map((d) => d.message).join(' ');
    this.errorMessage.set(details ? `${base} ${details}` : base);
  }
}
