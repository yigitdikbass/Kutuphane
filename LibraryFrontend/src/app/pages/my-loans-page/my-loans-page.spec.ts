import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyLoansPageComponent } from './my-loans-page';

describe('MyLoansPageComponent', () => {
  let component: MyLoansPageComponent;
  let fixture: ComponentFixture<MyLoansPageComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MyLoansPageComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(MyLoansPageComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});