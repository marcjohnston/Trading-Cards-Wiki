/**
 * Represents the client-side object to parse from the server-side JSON encoded JWT.
 **/
export class JwtClaims {
  public aud: string;
  public iss: string;
  public exp: string;
  public email: string;
  public email_verified: string;
  public username: string;
}
