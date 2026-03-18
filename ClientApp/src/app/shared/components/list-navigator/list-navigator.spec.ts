import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ListNavigator } from './list-navigator';

describe('ListNavigator', () => {
  let component: ListNavigator;
  let fixture: ComponentFixture<ListNavigator>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ListNavigator]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ListNavigator);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
