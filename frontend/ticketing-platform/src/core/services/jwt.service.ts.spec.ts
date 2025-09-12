import { TestBed } from '@angular/core/testing';

import { JwtServiceTs } from './jwt.service.ts';

describe('JwtServiceTs', () => {
  let service: JwtServiceTs;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(JwtServiceTs);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
