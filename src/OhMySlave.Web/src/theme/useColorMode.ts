import { useState, useEffect, useCallback } from 'react';
import { createTheme, Theme } from '@mui/material/styles';
import { lightThemeOptions, darkThemeOptions } from './theme';

const THEME_STORAGE_KEY = 'ohmyslave-theme-mode';

type ColorMode = 'light' | 'dark';

export function useColorMode() {
  const [mode, setMode] = useState<ColorMode>(() => {
    // 从 localStorage 读取保存的主题偏好
    const stored = localStorage.getItem(THEME_STORAGE_KEY);
    if (stored === 'dark' || stored === 'light') {
      return stored;
    }
    // 如果没有保存过，根据系统偏好设置
    if (typeof window !== 'undefined' && window.matchMedia('(prefers-color-scheme: dark)').matches) {
      return 'dark';
    }
    return 'light';
  });

  const [theme, setTheme] = useState<Theme>(() => {
    const options = mode === 'dark' ? darkThemeOptions : lightThemeOptions;
    return createTheme(options);
  });

  // 当 mode 变化时，更新 theme 并保存到 localStorage
  useEffect(() => {
    const options = mode === 'dark' ? darkThemeOptions : lightThemeOptions;
    const newTheme = createTheme(options);
    setTheme(newTheme);
    
    // 保存到 localStorage
    localStorage.setItem(THEME_STORAGE_KEY, mode);
    
    // 更新 HTML 属性，用于 CSS 变量
    document.documentElement.setAttribute('data-theme', mode);
    document.documentElement.style.colorScheme = mode;
  }, [mode]);

  const toggleColorMode = useCallback(() => {
    setMode((prevMode) => (prevMode === 'light' ? 'dark' : 'light'));
  }, []);

  const setColorMode = useCallback((newMode: ColorMode) => {
    setMode(newMode);
  }, []);

  return {
    mode,
    theme,
    toggleColorMode,
    setColorMode,
  };
}

export default useColorMode;
