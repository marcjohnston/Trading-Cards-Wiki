export class GetAccount {
  public emailAddress: string;
  public emailConfirmed: boolean;
  public lockedOutEnabled: boolean;
  public lockedOutEnd: Date;
  public roles: string[];
  public rights: string[];
  public roleRights: string[];
  public userName: string;
}
