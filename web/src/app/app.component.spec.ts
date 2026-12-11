import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { AppComponent } from './app.component';

describe('AppComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AppComponent],
      providers: [provideHttpClient()],
    }).compileComponents();
  });

  it('Angular_Sidebar_Disables_Other_HR_Menus_And_Activates_Fleet_And_Letters', () => {
    const fixture = TestBed.createComponent(AppComponent);
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;

    const disabledButtons = Array.from(compiled.querySelectorAll('button.nav-disabled')) as HTMLButtonElement[];
    expect(disabledButtons.map((b) => b.textContent?.trim())).toEqual(['Employees', 'Attendance', 'Payroll']);
    expect(disabledButtons.every((b) => b.disabled)).toBeTrue();

    const activeBtn = compiled.querySelector('button.nav-active') as HTMLButtonElement;
    expect(activeBtn).toBeTruthy();
    expect(activeBtn.disabled).toBeFalse();
    expect(activeBtn.textContent?.trim()).toContain('Fleet & HR Letters');
  });
});
