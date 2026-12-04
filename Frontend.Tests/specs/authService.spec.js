describe('AuthService', function () {
  var AuthService, $httpBackend, TokenStore;

  beforeEach(module('schoolApp'));
  beforeEach(inject(function (_AuthService_, _$httpBackend_, _TokenStore_) {
    AuthService = _AuthService_; $httpBackend = _$httpBackend_; TokenStore = _TokenStore_;
    TokenStore.clear();
  }));
  afterEach(function () {
    $httpBackend.verifyNoOutstandingExpectation();
    $httpBackend.verifyNoOutstandingRequest();
    TokenStore.clear();
  });

  it('stores the token and exposes the Teacher role after a successful login', function () {
    var token = fakeJwt({ name: 'Tina', role: 'Teacher' });
    $httpBackend.expectPOST('/api/auth/login', { email: 't@x.com', password: 'pw1234' })
      .respond(200, { token: token, name: 'Tina', role: 'Teacher' });

    var result;
    AuthService.login({ email: 't@x.com', password: 'pw1234' }).then(function (d) { result = d; });
    $httpBackend.flush();

    expect(result.role).toBe('Teacher');
    expect(AuthService.isLoggedIn()).toBe(true);
    expect(AuthService.isTeacher()).toBe(true);
    expect(AuthService.isStudent()).toBe(false);
  });

  it('does not store a token and rejects when login fails (401)', function () {
    $httpBackend.expectPOST('/api/auth/login').respond(401, { message: 'Invalid email or password.' });

    var error;
    AuthService.login({ email: 'a@x.com', password: 'bad' }).catch(function (r) { error = r; });
    $httpBackend.flush();

    expect(error.status).toBe(401);
    expect(AuthService.isLoggedIn()).toBe(false);
  });

  it('reports Student role and clears the token on logout', function () {
    TokenStore.set(fakeJwt({ name: 'Sam', role: 'Student' }));
    expect(AuthService.isStudent()).toBe(true);
    expect(AuthService.isTeacher()).toBe(false);

    AuthService.logout();
    expect(AuthService.isLoggedIn()).toBe(false);
    expect(AuthService.role()).toBeNull();
  });
});
