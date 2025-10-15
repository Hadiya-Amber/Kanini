import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AdminPrescriptions } from './prescriptions';

describe('AdminPrescriptions', () => {
  let component: AdminPrescriptions;
  let fixture: ComponentFixture<AdminPrescriptions>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminPrescriptions]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AdminPrescriptions);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});