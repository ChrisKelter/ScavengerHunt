export interface ScoreboardEntry {
  name: string;
  score: number;
}

export interface DetailedScoreboardEntry extends ScoreboardEntry {
  members: [string];
}
