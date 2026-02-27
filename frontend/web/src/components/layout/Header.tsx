'use client';
import Link from 'next/link';
import { useState } from 'react';
import { Newspaper, Menu, X } from 'lucide-react';

const NAV_LINKS = [
  { href: '/', label: 'Home' },
  { href: '/?category=technology', label: 'Technology' },
  { href: '/?category=world', label: 'World' },
  { href: '/?category=politics', label: 'Politics' },
  { href: '/?category=business', label: 'Business' },
  { href: '/?category=sports', label: 'Sports' },
];

export default function Header() {
  const [open, setOpen] = useState(false);

  return (
    <header className="border-b border-gray-100 bg-white sticky top-0 z-10 shadow-sm">
      <div className="max-w-6xl mx-auto px-4 h-14 flex items-center justify-between">
        <Link href="/" className="flex items-center gap-2 font-bold text-lg text-gray-900">
          <Newspaper className="w-5 h-5 text-blue-600" />
          NewsPlatform
        </Link>

        {/* Desktop nav */}
        <nav className="hidden md:flex gap-6 text-sm text-gray-600">
          {NAV_LINKS.map(l => (
            <Link key={l.href} href={l.href} className="hover:text-gray-900 transition-colors">
              {l.label}
            </Link>
          ))}
        </nav>

        {/* Hamburger button */}
        <button
          className="md:hidden p-2 text-gray-600 hover:text-gray-900 transition-colors"
          onClick={() => setOpen(o => !o)}
          aria-label="Toggle menu"
        >
          {open ? <X className="w-5 h-5" /> : <Menu className="w-5 h-5" />}
        </button>
      </div>

      {/* Mobile menu */}
      {open && (
        <div className="md:hidden border-t border-gray-100 bg-white">
          <nav className="flex flex-col px-4 py-2">
            {NAV_LINKS.map(l => (
              <Link
                key={l.href}
                href={l.href}
                onClick={() => setOpen(false)}
                className="py-2.5 text-sm text-gray-700 hover:text-blue-600 border-b border-gray-50 last:border-0 transition-colors"
              >
                {l.label}
              </Link>
            ))}
          </nav>
        </div>
      )}
    </header>
  );
}
