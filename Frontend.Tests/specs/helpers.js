// Builds an unsigned fake JWT whose payload carries the given claims.
window.fakeJwt = function (claims) {
  return 'header.' + btoa(JSON.stringify(claims)) + '.signature';
};
