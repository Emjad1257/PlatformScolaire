import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DirectorRegister } from './director-register.component';

describe('DirectorRegister', () => {
  let component: DirectorRegister;
  let fixture: ComponentFixture<DirectorRegister>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DirectorRegister],
    }).compileComponents();

    fixture = TestBed.createComponent(DirectorRegister);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
