import { TestBed } from '@angular/core/testing';

import { ClientServoce } from './client-servoce';

describe('ClientServoce', () => {
  let service: ClientServoce;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ClientServoce);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
