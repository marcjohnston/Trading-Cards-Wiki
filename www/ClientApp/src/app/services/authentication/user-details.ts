/**
 * Represents the parsed JWT.  The properties of the JWT are ALWAYS strings so the data types of each property will always be a string.  This object is
 * NOT a representation of the GetUser object.
 **/
export class UserDetails {
  public aud: string;
  public iss: string;
  public exp: Date;
  public email: string;
  public emailVerified: boolean;
  public jwt: string;
  public rights: string[];
  public username: string;
}
