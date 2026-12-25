. ./swfn.sh
step "14 chapter 1 finished, Next leads into chapter 2 (seen before): ad"; ready; python3 wt.py gap0.cs | cut -c1-20; python3 wt.py ch1done.cs | cut -c1-90; python3 wt.py toworld.cs ENTER=true | cut -c1-30; sleep 5; st; endad
step "15 Next again inside chapter 2: no ad"; ready; python3 wt.py gap0.cs | cut -c1-20; python3 wt.py toworld.cs ENTER=true | cut -c1-30; sleep 5; st
python3 wt.py call read_console '{"action":"get","types":["error"],"count":20,"include_stacktrace":false}' | tr ',' '\n' | grep -i "exception\|nullref" | head -3; echo "(errors above, if any)"
python3 wt.py call manage_editor '{"action":"stop"}' | cut -c1-60
