import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ScoreboardAdminComponent } from './scoreboard-admin.component';

describe('ScoreboardAdminComponent', () => {
  let component: ScoreboardAdminComponent;
  let fixture: ComponentFixture<ScoreboardAdminComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ScoreboardAdminComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ScoreboardAdminComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
