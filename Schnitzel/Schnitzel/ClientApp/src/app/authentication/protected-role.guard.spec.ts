import { TestBed } from '@angular/core/testing';

import { ProtectedRoleGuard } from './protected-role.guard';

describe('ProtectedRoleGuard', () => {
  let guard: ProtectedRoleGuard;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    guard = TestBed.inject(ProtectedRoleGuard);
  });

  it('should be created', () => {
    expect(guard).toBeTruthy();
  });
});
