export interface Lesson {
  id: number;
  interview: string;
  hasCode: boolean;
  title: string;
  guide: string;
  task: string;
  question: string;
  options: string[];
  prompt: string;
  hint: string;
  doc: string;
  video: string;
}
export interface State {
  version: number;
  passed: number;
  streak: number;
  balance: number;
  xp: { module: number; review: number; dailyPenalty: number };
  today: number;
  rest: boolean;
  result: boolean[] | null;
  topics: { name: string; lab: string; lessons: Lesson[] }[];
  shop: { name: string; price: number }[];
  entries: { day: string; label: string; delta: number }[];
}
