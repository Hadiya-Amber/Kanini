import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AdminMedicines } from './medicines';

describe('AdminMedicines', () => {
  let component: AdminMedicines;
  let fixture: ComponentFixture<AdminMedicines>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminMedicines]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AdminMedicines);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});