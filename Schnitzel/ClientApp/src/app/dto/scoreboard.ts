export interface ScoreboardEntry {
  name: string;
  score: number;
  rank: number;
}

export interface DetailedScoreboardEntry extends ScoreboardEntry {
  teamId: string;
  members: [string];
}
