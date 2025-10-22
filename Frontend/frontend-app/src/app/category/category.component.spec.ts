import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { Category } from './category.component';

describe('Category', () => {
  let component: Category;
  let fixture: ComponentFixture<Category>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [Category ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(Category);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
