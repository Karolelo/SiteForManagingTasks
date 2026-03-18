import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ErrorWarningDialog } from './error-warning-dialog';

describe('ErrorWarningDialog', () => {
  let component: ErrorWarningDialog;
  let fixture: ComponentFixture<ErrorWarningDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ErrorWarningDialog]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ErrorWarningDialog);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
