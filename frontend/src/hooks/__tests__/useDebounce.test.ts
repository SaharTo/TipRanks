import { describe, it, expect, beforeEach, afterEach, vi } from "vitest";
import { renderHook, act } from "@testing-library/react";
import { useDebounce } from "../useDebounce";

describe("useDebounce", () => {
  beforeEach(() => {
    vi.useFakeTimers();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it("returns initial value immediately", () => {
    const { result } = renderHook(() => useDebounce("test", 500));
    expect(result.current).toBe("test");
  });

  it("debounces value changes", async () => {
    const { result, rerender } = renderHook(
      ({ value, delay }) => useDebounce(value, delay),
      {
        initialProps: { value: "initial", delay: 500 },
      }
    );

    expect(result.current).toBe("initial");

    rerender({ value: "updated", delay: 500 });

    // Should still be initial value
    expect(result.current).toBe("initial");

    // Fast-forward time
    await act(async () => {
      vi.advanceTimersByTime(500);
    });

    expect(result.current).toBe("updated");
  });

  it("resets timer on rapid changes", async () => {
    const { result, rerender } = renderHook(
      ({ value, delay }) => useDebounce(value, delay),
      {
        initialProps: { value: "value1", delay: 500 },
      }
    );

    rerender({ value: "value2", delay: 500 });
    await act(async () => {
      vi.advanceTimersByTime(300);
    });

    rerender({ value: "value3", delay: 500 });
    await act(async () => {
      vi.advanceTimersByTime(300);
    });

    // Should still be initial value (timer reset)
    expect(result.current).toBe("value1");

    // Complete the delay
    await act(async () => {
      vi.advanceTimersByTime(200);
    });

    expect(result.current).toBe("value3");
  });
});
