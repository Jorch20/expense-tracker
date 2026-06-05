import type { ReactNode } from "react";

import "./Layout.css";

interface Props {
  children: ReactNode;
}

function Layout({ children }: Props) {
  return (
    <div className="layout">
      <div className="container">
        {children}
      </div>
    </div>
  );
}

export default Layout;