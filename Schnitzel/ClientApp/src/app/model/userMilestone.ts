import { milestone } from "./milestone";
import { MilestoneStatus } from "./milestoneStatus";
import { User } from "./user";

export class userMilestone {
  constructor(
    public id: string,
    public milestone: milestone,
    public status: MilestoneStatus,
    public user: User,
    public createObjectDateTime: Date,
    public updateObjectDateTime: Date
  ) {
  }
}
